<script setup lang="ts">
import { ref } from 'vue'
import Input from '@/components/ui/input/Input.vue'

defineProps<{
  email: string
  error: string
  isLoading?: boolean
}>()

const emit = defineEmits<{
  (e: 'cancel'): void
  (e: 'confirm', code: string): void
  (e: 'resend'): void
}>()

const code = ref('')
</script>

<template>
  <div class="fixed inset-0 z-50 flex items-center justify-center px-4">
    <div class="absolute inset-0 bg-black/30 backdrop-blur-sm" @click="emit('cancel')" />

    <form
      class="relative z-10 w-full max-w-md rounded-[28px] border bg-background p-6 shadow-xl"
      role="dialog"
      aria-modal="true"
      aria-labelledby="confirm-email-title"
      @submit.prevent="emit('confirm', code)"
    >
      <h2 id="confirm-email-title" class="text-xl font-semibold tracking-tight">
        {{ $t('auth.confirmEmailTitle') }}
      </h2>

      <p class="mt-3 text-sm leading-6 text-foreground/70">
        {{ $t('auth.confirmEmailDescription', { email }) }}
      </p>

      <Input
        v-model="code"
        type="text"
        inputmode="numeric"
        maxlength="6"
        autocomplete="one-time-code"
        :placeholder="$t('auth.codePlaceholder')"
        :disabled="isLoading"
        class="mt-5 block h-14 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 text-center text-2xl tracking-[0.5em] text-black focus:border-black focus:bg-white focus:outline-none"
      />

      <p v-if="error" role="alert" class="mt-3 text-sm text-red-700">{{ error }}</p>

      <div class="mt-6 flex items-center justify-between gap-3">
        <button
          type="button"
          class="text-sm text-foreground/60 underline underline-offset-2 transition hover:text-foreground disabled:opacity-50"
          :disabled="isLoading"
          @click="emit('resend')"
        >
          {{ $t('auth.resendCode') }}
        </button>

        <div class="flex gap-3">
          <button
            type="button"
            class="rounded-full border px-5 py-2.5 text-sm font-medium transition hover:bg-accent disabled:opacity-50"
            :disabled="isLoading"
            @click="emit('cancel')"
          >
            {{ $t('common.cancel') }}
          </button>

          <button
            type="submit"
            class="rounded-full bg-foreground px-5 py-2.5 text-sm font-medium text-background transition hover:opacity-80 disabled:cursor-not-allowed disabled:opacity-50"
            :disabled="isLoading || code.length !== 6"
          >
            {{ $t('auth.confirmCode') }}
          </button>
        </div>
      </div>
    </form>
  </div>
</template>
