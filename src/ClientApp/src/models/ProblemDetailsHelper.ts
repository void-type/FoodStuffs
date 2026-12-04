// The shape of an application/problem+json response (RFC 9457) as written by ASP.NET Core.
export interface ProblemDetailsResponse {
  type?: string | null;
  title?: string | null;
  status?: number | null;
  detail?: string | null;
  traceId?: string | null;
  // Field name to messages. On a 400, from a domain failure or a request that couldn't be bound. The empty key is for
  // an error that isn't about one field.
  errors?: Record<string, string[]> | null;
  // The codes of the domain failures, if they have any.
  codes?: string[] | null;
}

// One error to show, optionally next to the input with the name in uiHandle.
export interface ApiFailure {
  message: string;
  uiHandle?: string | null;
}

const DEFAULT_SERVER_ERROR = 'The server encountered an error. Try again or contact the administrator.';

function isObject(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !(value instanceof Error);
}

export default class ProblemDetailsHelper {
  /** A framework error response. An error with no JSON body (or a non-JSON one from a proxy) isn't one. */
  static isProblemDetails(error: unknown): error is ProblemDetailsResponse {
    return isObject(error) && (typeof error.title === 'string' || isObject(error.errors));
  }

  /** Whether a problem has an error for the field, like a domain failure with that UI handle. */
  static hasFieldError(error: unknown, fieldName: string): boolean {
    return ProblemDetailsHelper.isProblemDetails(error)
      && isObject(error.errors)
      && Object.hasOwn(error.errors, fieldName);
  }

  /**
   * Convert an error key to the field name the inputs use. The server sends the names of the JSON properties (`name`)
   * or the UI handle of a domain failure, which are used as they are. A key that points into a collection
   * (`groceryItems[0].quantity`) is the collection's name. The empty key is an error that isn't about one field.
   */
  static fieldNameFromPath(path: string): string | null {
    const first = path.replace(/^\$\.?/, '').split('.')[0]?.replace(/\[\d*\]/g, '');

    if (!first) {
      return null;
    }

    return first.charAt(0).toLowerCase() + first.slice(1);
  }

  /** One failure per message of a problem. A problem without `errors` becomes a single failure of the title. */
  static toFailures(problem: ProblemDetailsResponse): ApiFailure[] {
    const failures: ApiFailure[] = [];

    Object.entries(problem.errors ?? {}).forEach(([path, messages]) => {
      const uiHandle = ProblemDetailsHelper.fieldNameFromPath(path);
      (messages ?? []).forEach(message => failures.push({ message, uiHandle }));
    });

    if (failures.length === 0) {
      failures.push({ message: problem.title || 'The request was not valid.', uiHandle: null });
    }

    return failures;
  }

  /** The failures of an error response that are for a field, for marking inputs. None when it isn't a problem or has no field errors. */
  static fieldFailuresFrom(error: unknown): Array<ApiFailure & { uiHandle: string }> {
    if (!ProblemDetailsHelper.isProblemDetails(error)) {
      return [];
    }

    return Object.entries(error.errors ?? {}).flatMap(([path, messages]) => {
      const uiHandle = ProblemDetailsHelper.fieldNameFromPath(path);

      return uiHandle
        ? (messages ?? []).map(message => ({ message, uiHandle }))
        : [];
    });
  }

  /** The text for an unhandled server error, with the trace ID so the user can report it. */
  static toServerErrorMessage(error: unknown): string {
    if (!ProblemDetailsHelper.isProblemDetails(error)) {
      return DEFAULT_SERVER_ERROR;
    }

    const title = error.title || DEFAULT_SERVER_ERROR;

    if (!error.traceId) {
      return title;
    }

    return `${title} Reference: ${error.traceId}`;
  }
}
