<script setup lang="ts">
import { reactive, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import axios from 'axios'
import { useI18n } from 'vue-i18n'
import { toast } from 'vue-sonner'
import Button from '@/components/ui/button/Button.vue'
import PasswordInput from '@/components/inputs/PasswordInput.vue'
import { useLocalePath } from '@/composables/useLocalePath'
import { useAuthStore } from '@/stores/authStore'
import { isPasswordLengthOk } from '@/composables/useAuthValidation'

const route = useRoute()
const router = useRouter()
const { t } = useI18n()
const localePath = useLocalePath()
const authStore = useAuthStore()
const isSubmitting = ref(false)
const values = reactive({ password: '', confirmPassword: '' })
const errors = reactive({ password: '', confirmPassword: '', form: '' })

// Token comes from the link in the email
const token = typeof route.query.token === 'string' ? route.query.token : ''

const handleSubmit = async (): Promise<void> => {
  if (isSubmitting.value) return

  errors.form = ''
  errors.password = !isPasswordLengthOk(values.password) ? t('auth.passwordLength') : ''
  errors.confirmPassword = values.confirmPassword !== values.password ? t('auth.passwordMismatch') : ''
  if (errors.password || errors.confirmPassword) return

  if (!token) {
    errors.form = t('auth.resetLinkInvalid')
    return
  }

  isSubmitting.value = true
  try {
    await authStore.resetPassword(token, values.password, values.confirmPassword)
    toast.success(t('auth.resetSuccess'), { position: 'bottom-right' })
    await router.push(localePath('/login'))
  } catch (error) {
    if (axios.isAxiosError(error) && error.response?.status === 400) errors.form = t('auth.resetLinkInvalid')
    else if (axios.isAxiosError(error) && error.response?.status === 429) errors.form = t('auth.tooManyAttempts')
    else errors.form = t('auth.unexpectedError')
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <div class="flex min-h-screen items-center justify-center bg-white px-4 sm:px-6 lg:px-8">
    <div class="w-full max-w-2xl rounded-[32px] border border-black/10 bg-white">
      <section class="flex w-full items-center justify-center px-6 py-10 sm:px-10 lg:px-12 xl:px-16">
        <div class="w-full max-w-md">
          <div class="flex justify-center">
            <RouterLink
              :to="localePath('/home')"
              class="inline-flex text-4xl font-semibold tracking-tight text-black transition hover:opacity-80"
            >
              Relora
            </RouterLink>
          </div>

          <div class="mt-8">
            <p class="text-[11px] uppercase tracking-[0.24em] text-black/40">
              {{ $t('auth.resetPassword') }}
            </p>

            <h1 class="mt-3 text-3xl font-semibold tracking-tight text-black sm:text-4xl">
              {{ $t('auth.resetTitle') }}
            </h1>

            <p class="mt-3 text-sm leading-6 text-black/60 sm:text-base">
              {{ $t('auth.resetDescription') }}
            </p>
          </div>

          <form novalidate class="mt-8 space-y-5" @submit.prevent="handleSubmit">
            <p v-if="errors.form" role="alert" class="rounded-2xl border border-red-200 bg-red-50 p-4 text-sm text-red-800">
              {{ errors.form }}
            </p>

            <div>
              <label for="password" class="block text-sm font-medium text-black">
                {{ $t('auth.newPassword') }}
              </label>
              <div class="mt-2">
                <PasswordInput
                  v-model="values.password"
                  :class="errors.password ? 'border-red-600 bg-red-50 focus:border-red-600' : ''"
                  :disabled="isSubmitting"
                  id="password"
                  name="password"
                  required
                  autocomplete="new-password"
                  :placeholder="$t('auth.newPasswordPlaceholder')"
                  class="block h-12 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 pr-12 text-black placeholder:text-black/35 focus:border-black focus:bg-white focus:outline-none"
                />
                <p v-if="errors.password" class="mt-2 text-sm text-red-700" aria-live="polite">{{ errors.password }}</p>
                <p v-else class="mt-2 text-sm text-black/60">{{ $t('auth.passwordHint') }}</p>
              </div>
            </div>

            <div>
              <label for="confirmPassword" class="block text-sm font-medium text-black">
                {{ $t('auth.confirmPassword') }}
              </label>
              <div class="mt-2">
                <PasswordInput
                  v-model="values.confirmPassword"
                  :class="errors.confirmPassword ? 'border-red-600 bg-red-50 focus:border-red-600' : ''"
                  :disabled="isSubmitting"
                  id="confirmPassword"
                  name="confirmPassword"
                  required
                  autocomplete="new-password"
                  :placeholder="$t('auth.repeatNewPasswordPlaceholder')"
                  class="block h-12 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 pr-12 text-black placeholder:text-black/35 focus:border-black focus:bg-white focus:outline-none"
                />
                <p v-if="errors.confirmPassword" class="mt-2 text-sm text-red-700" aria-live="polite">{{ errors.confirmPassword }}</p>
              </div>
            </div>

            <div class="pt-2">
              <Button
                type="submit"
                :disabled="isSubmitting"
                class="flex h-12 w-full items-center justify-center rounded-full bg-black px-5 text-sm font-medium text-white transition hover:bg-black/90"
              >
                {{ $t(isSubmitting ? 'auth.saving' : 'auth.saveNewPassword') }}
              </Button>
            </div>
          </form>

          <div class="mt-6 text-sm text-black/55">
            {{ $t('auth.changedMind') }}
            <RouterLink
              :to="localePath('/login')"
              class="font-medium text-black transition hover:text-black/70"
            >
              {{ $t('auth.backToSignIn') }}
            </RouterLink>
          </div>
        </div>
      </section>
    </div>
  </div>
</template>
