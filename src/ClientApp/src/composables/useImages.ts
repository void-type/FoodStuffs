import type { ImagesUploadParams } from '@/api/data-contracts';
import type { HttpResponse } from '@/api/http-client';
import type { ModalParameters } from '@/models/ModalParameters';
import { ref } from 'vue';
import ApiHelper from '@/models/ApiHelper';
import { clamp } from '@/models/FormatHelper';
import useAppStore from '@/stores/appStore';
import useMessageStore from '@/stores/messageStore';

// The parts of an image owner's API response that this composable reads.
interface ImageOwnerResponse {
  images?: string[];
  pinnedImage?: string | null;
}

interface UseImagesOptions {
  getOwnerId: () => number;
  // Builds the upload query that identifies the owner, such as `{ recipeId: id }`.
  getUploadParams: (ownerId: number) => ImagesUploadParams;
  fetchOwner: (ownerId: number) => Promise<ImageOwnerResponse>;
  // Runs after images change, such as refreshing a list that shows the owner's default image.
  onImagesChanged?: () => Promise<unknown>;
}

// Image state and actions for the recipe or grocery item being edited.
export default function useImages(options: UseImagesOptions) {
  const api = ApiHelper.client;
  const appStore = useAppStore();
  const messageStore = useMessageStore();

  const images = ref<string[]>([]);
  // The image the carousel should show after the next change.
  const suggestedImage = ref<string | null>(null);
  const pinnedImage = ref<string | null>(null);

  function applyImages(owner: ImageOwnerResponse) {
    images.value = owner.images || [];
    pinnedImage.value = owner.pinnedImage || null;
  }

  // Use when the owner itself was loaded or replaced.
  function setSource(owner: ImageOwnerResponse) {
    applyImages(owner);
    suggestedImage.value = null;
  }

  async function refresh() {
    try {
      applyImages(await options.fetchOwner(options.getOwnerId()));
    } catch (error) {
      messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
    }
  }

  async function onImagesChanged() {
    await Promise.all([
      refresh(),
      options.onImagesChanged?.(),
    ]);
  }

  async function uploadImage(file: File) {
    try {
      const response = await api().imagesUpload(
        options.getUploadParams(options.getOwnerId()),
        { file },
      );

      if (response.data.message) {
        messageStore.setSuccessMessage(response.data.message);
      }

      suggestedImage.value = response.data.id || null;
      await onImagesChanged();
    } catch (error) {
      messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
    }
  }

  function deleteImage(name: string) {
    async function deleteNow() {
      try {
        const response = await api().imagesDelete({ name });

        if (response.data.message) {
          messageStore.setSuccessMessage(response.data.message);
        }

        const suggestedImageIndex = clamp(
          images.value.indexOf(name) - 1,
          0,
          images.value.length - 1,
        );
        suggestedImage.value = images.value[suggestedImageIndex] || null;
        await onImagesChanged();
      } catch (error) {
        messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
      }
    }

    const parameters: ModalParameters = {
      title: 'Delete image',
      description: 'Do you really want to delete this image?',
      okAction: deleteNow,
    };

    appStore.showModal(parameters);
  }

  async function pinImage(name: string) {
    try {
      const response = await api().imagesPin({ name });

      if (response.data.message) {
        messageStore.setSuccessMessage(response.data.message);
      }

      suggestedImage.value = name;
      await onImagesChanged();
    } catch (error) {
      messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
    }
  }

  return {
    images,
    suggestedImage,
    pinnedImage,
    setSource,
    uploadImage,
    deleteImage,
    pinImage,
  };
}
