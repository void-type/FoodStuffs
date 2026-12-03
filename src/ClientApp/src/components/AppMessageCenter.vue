<script lang="ts" setup>
import type { Message } from '@/stores/messageStore';
import { storeToRefs } from 'pinia';
import { computed } from 'vue';
import useMessageStore from '@/stores/messageStore';

const messageStore = useMessageStore();
const { messages } = storeToRefs(messageStore);
const { clearMessage } = messageStore;

interface DisplayedMessage {
  // Stable while the alert is shown, even when the first member of a group clears. A changing key would replay the transition.
  key: string;
  message: Message;
  // Every stored message the displayed one stands for.
  members: Message[];
}

// Messages with the same text show once with a count, like a validation failure repeated for each row in error.
// All of them stay in the store, so each field in error is still marked. Messages with an action never collapse.
const displayedMessages = computed(() => {
  const groups = new Map<string, DisplayedMessage>();
  const displayed: DisplayedMessage[] = [];

  messages.value.forEach((message) => {
    const groupKey = message.action
      ? null
      : `${message.isError}|${message.text}`;
    const group = groupKey === null
      ? undefined
      : groups.get(groupKey);

    if (group) {
      group.members.push(message);
      return;
    }

    const entry = {
      key: groupKey ?? `id-${message.id}`,
      message,
      members: [message],
    };
    displayed.push(entry);

    if (groupKey !== null) {
      groups.set(groupKey, entry);
    }
  });

  return displayed;
});

function onClose(entry: DisplayedMessage) {
  entry.members.forEach(clearMessage);
}

async function onAction(message: Message) {
  clearMessage(message);
  await message.action?.handler();
}
</script>

<template>
  <div id="message-center" class="sticky-bottom d-print-none">
    <transition-group v-if="messages.length > 0" name="list" class="alert-wrapper" tag="div" appear>
      <div
        v-for="entry in displayedMessages"
        :key="entry.key"
        class="alert alert-dismissible" :class="{
          'alert-danger': entry.message.isError,
          'alert-success': !entry.message.isError,
        }"
      >
        {{ entry.message.text }}
        <span v-if="entry.members.length > 1" class="badge rounded-pill text-bg-secondary ms-1">×{{ entry.members.length }}</span>
        <button
          v-if="entry.message.action"
          type="button"
          class="btn btn-link text-body-emphasis fw-semibold p-0 ms-2 align-baseline"
          @click="onAction(entry.message)"
        >
          {{ entry.message.action.label }}
        </button>
        <button
          type="button"
          class="btn-close"
          aria-label="Close message"
          @click="onClose(entry)"
        />
      </div>
    </transition-group>
  </div>
</template>

<style lang="scss" scoped>
#message-center {
  z-index: 999;
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  width: 100%;
  display: flex;
  justify-content: center;
  pointer-events: none;

  div.alert-wrapper {
    width: 90%;
    max-width: 400px;
    margin: 0;
    pointer-events: auto;

    div.alert {
      margin: 0;
      margin-bottom: 0.2em;
      --bs-alert-padding-x: 1rem;
      --bs-alert-padding-y: 0.5rem;
    }

    .list-move,
    .list-enter-active,
    .list-leave-active {
      transition: all 0.3s ease;
    }

    .list-leave-active {
      position: absolute;
      left: 0;
      right: 0;
      width: 100%;
    }

    .list-enter-from {
      opacity: 0;
      transform: translateX(60px);
    }

    .list-leave-to {
      opacity: 0;
      transform: translateX(-60px);
    }

    .alert-dismissible .btn-close {
      padding: 0.8rem 1rem;
    }
  }
}
</style>
