import type { IFailure } from '@/api/data-contracts';
import type { HttpResponse } from '@/api/http-client';
import { defineStore } from 'pinia';
import ProblemDetailsHelper from '@/models/ProblemDetailsHelper';

const DEFAULT_TIMEOUT = 5;

let nextId = 0;

interface MessageAction {
  label: string;
  handler: () => void | Promise<void>;
}

interface MessageOptions {
  action?: MessageAction;
  // Seconds before the message clears. undefined = default, 0 = never.
  autoClear?: number;
  // A new message replaces any existing message with the same key, even if the text differs.
  key?: string;
}

export interface Message {
  timeout?: number;
  text: string;
  fieldName: string | null;
  isError: boolean;
  // undefined = default, 0 = never
  autoClear?: number;
  // Optional button shown in the message, e.g. Undo.
  action?: MessageAction;
  // Groups messages from related actions so rapid repeats replace each other instead of stacking.
  key?: string;
  id?: number;
}

interface MessageStoreState {
  messages: Array<Message>;
}

export default defineStore('message', {
  state: (): MessageStoreState => ({
    messages: [],
  }),

  getters: {
    isFieldInError: state => (fieldName: string) =>
      state.messages.some(x => x.fieldName === fieldName && x.isError === true),
  },

  actions: {
    setApiFailureMessages(response: HttpResponse<unknown, unknown>) {
      if (response === undefined || response === null) {
        this.setErrorMessage('Cannot connect to server.');
        return;
      }

      if (response.status === 401 || response.status === 403) {
        this.setErrorMessage('You are not authorized for this server endpoint.');
      } else if (response.status === 404) {
        this.setErrorMessage('Server responded with endpoint not found.');
      } else if (response.status >= 500) {
        // An unhandled exception is a ProblemDetails. A proxy or an empty body gives no usable error.
        this.setErrorMessage(ProblemDetailsHelper.toServerErrorMessage(response.error));
      } else if (ProblemDetailsHelper.isFailureSet(response.error)) {
        this.setValidationErrorMessages(response.error.items || []);
      } else if (ProblemDetailsHelper.isProblemDetails(response.error)) {
        // The request couldn't be bound or validated before it reached a domain handler.
        this.setValidationErrorMessages(ProblemDetailsHelper.toFailures(response.error));
      } else {
        this.setErrorMessage(
          'Something went wrong. Try refreshing your browser or contact the administrator.',
        );
      }
    },

    clearMessages() {
      this.messages.length = 0;
    },

    clearMessage(message: Message) {
      clearTimeout(message.timeout);

      const index = this.messages.indexOf(message);
      if (index > -1) {
        this.messages.splice(index, 1);
      }
    },

    pushMessage(message: Message) {
      const matchingMessage = this.messages.find(
        x => message.key
          ? x.key === message.key
          : x.fieldName === message.fieldName && x.text === message.text,
      );

      if (matchingMessage) {
        this.clearMessage(matchingMessage);
      }

      if (typeof message.autoClear === 'undefined') {
        message.autoClear = DEFAULT_TIMEOUT;
      }

      if (typeof message.id === 'undefined') {
        message.id = nextId;
        nextId += 1;
      }

      this.messages.push(message);

      if (message.autoClear > 0) {
        message.timeout = setTimeout(() => {
          this.clearMessage(message);
        }, message.autoClear * 1000);
      }
    },

    setSuccessMessage(message: string, options: MessageOptions = {}) {
      this.pushMessage({
        text: message,
        fieldName: null,
        isError: false,
        action: options.action,
        autoClear: options.autoClear,
        key: options.key,
      });
    },

    setErrorMessage(message: string) {
      this.pushMessage({
        text: message,
        fieldName: null,
        isError: true,
      });
    },

    setValidationErrorMessages(failures: IFailure[]) {
      failures.forEach((x) => {
        this.pushMessage({
          text: x.message || '',
          fieldName: x.uiHandle || null,
          isError: true,
        });
      });
    },
  },
});
