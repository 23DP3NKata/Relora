<script setup lang="ts">
import Button from '@/components/ui/button/Button.vue'
import Input from '@/components/ui/input/Input.vue'
import PasswordInput from '@/components/inputs/PasswordInput.vue'
import { LoaderCircle } from 'lucide-vue-next'
import { onMounted, reactive, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import axios from 'axios'
import ConfirmEmailModal from '@/components/modals/ConfirmEmailModal.vue'
import { useI18n } from 'vue-i18n'
import { useAuthStore } from '@/stores/authStore'
import { toast } from 'vue-sonner'
import { useLocalePath } from '@/composables/useLocalePath'
import { useAuthValidation } from '@/composables/useAuthValidation'

const router = useRouter()
const route = useRoute()
const localePath = useLocalePath()
const { t } = useI18n()
const authStore = useAuthStore()
const form = ref<HTMLFormElement | null>(null)
const isSubmitting = ref(false)
const values = reactive({ username: '', email: '', password: '', confirmPassword: '' })
const { errors, touched, errorMessage, validate, edit, submit, showError } = useAuthValidation(values)

const showCodeModal = ref(false)
const codeError = ref('')

// Step 1: send the code to the email
const handleRegister = async (): Promise<void> => {
  if (isSubmitting.value) return
  isSubmitting.value = true

  try {
    if (!await submit(form.value)) return
    await authStore.register(values.username, values.email, values.password, values.confirmPassword)
    codeError.value = ''
    showCodeModal.value = true
  } catch (error) {
    await showError(error, form.value)
  } finally {
    isSubmitting.value = false
  }
}

// Step 2: check the code and create the account
const confirmCode = async (email: string, code: string): Promise<void> => {
  if (isSubmitting.value) return
  isSubmitting.value = true
  codeError.value = ''

  try {
    await authStore.confirmRegistration(email, code)
    showCodeModal.value = false
    await router.push(localePath('/home'))
    toast.success(t('auth.registerSuccess'), { position: 'bottom-right' })
  } catch (error) {
    codeError.value = axios.isAxiosError(error) && error.response?.status === 400
      ? t('auth.codeInvalid')
      : t('auth.unexpectedError')
    // Opened from the email link, the modal is not visible
    if (!showCodeModal.value) toast.error(codeError.value, { position: 'bottom-right' })
  } finally {
    isSubmitting.value = false
  }
}

const resendCode = async (): Promise<void> => {
  try {
    await authStore.register(values.username, values.email, values.password, values.confirmPassword)
    toast.success(t('auth.codeResent'), { position: 'bottom-right' })
  } catch {
    codeError.value = t('auth.unexpectedError')
  }
}

// Confirmation link from the email: /register?email=...&code=...
onMounted(() => {
  const email = route.query.email
  const code = route.query.code
  if (typeof email === 'string' && typeof code === 'string') {
    confirmCode(email, code)
  }
})
</script>

<template>
  <div class="min-h-screen bg-white px-4 py-6 sm:px-6 lg:px-8">
    <ConfirmEmailModal
      v-if="showCodeModal"
      :email="values.email"
      :error="codeError"
      :is-loading="isSubmitting"
      @cancel="showCodeModal = false"
      @confirm="code => confirmCode(values.email, code)"
      @resend="resendCode"
    />

    <div class="mx-auto flex min-h-[calc(100vh-3rem)] max-w-5xl overflow-hidden rounded-[32px] border border-black/10 bg-white">
      <div class="flex w-full flex-col lg:flex-row">
        <section class="flex w-full items-center justify-center px-6 py-10 sm:px-10 lg:w-[48%] lg:px-12 xl:px-16">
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
                {{ $t('auth.registerEyebrow') }}
              </p>

              <h1 class="mt-3 text-3xl font-semibold tracking-tight text-black sm:text-4xl">
                {{ $t('auth.registerTitle') }}
              </h1>

              <p class="mt-3 text-sm leading-6 text-black/60 sm:text-base">
                {{ $t('auth.registerDescription') }}
              </p>
            </div>

            <form ref="form" :aria-busy="isSubmitting" novalidate @submit.prevent="handleRegister" class="mt-8 space-y-5">
              <div v-if="errorMessage" tabindex="-1" data-error-summary role="alert" class="rounded-2xl border border-red-200 bg-red-50 p-4 text-sm text-red-800 focus-visible:outline-2 focus-visible:outline-red-600">
                <p class="font-medium">{{ errorMessage }}</p>
                <ul v-if="Object.values(errors).some(Boolean)" class="mt-2 space-y-1">
                  <template v-for="(message, field) in errors" :key="field">
                    <li v-if="message">
                      <a :href="`#${field}`" class="underline underline-offset-2" @click.prevent="form?.querySelector<HTMLInputElement>(`#${field}`)?.focus()">{{ message }}</a>
                    </li>
                  </template>
                </ul>
              </div>

              <div>
                <label for="username" class="block text-sm font-medium text-black">
                  {{ $t('auth.username') }}
                </label>
                <div class="mt-2">
                  <Input
                    v-model="values.username"
                    @blur="touched.username = true; validate('username')"
                    @update:model-value="edit('username')"
                    :aria-invalid="Boolean(errors.username)"
                    :aria-describedby="errors.username ? 'username-error' : 'username-hint'"
                    :class="errors.username ? 'border-red-600 bg-red-50 focus:border-red-600 focus-visible:ring-red-600' : ''"
                    id="username"
                    type="text"
                    name="username"
                    :disabled="isSubmitting"
                    required
                    autocomplete="username"
                    :placeholder="$t('auth.usernamePlaceholder')"
                    class="block h-12 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 text-black placeholder:text-black/35 focus:border-black focus:bg-white focus:outline-none"
                  />
                  <p v-if="errors.username" id="username-error" class="mt-2 text-sm text-red-700" aria-live="polite">{{ errors.username }}</p>
                  <p v-else id="username-hint" class="mt-2 text-sm text-black/60">{{ $t('auth.usernameHint') }}</p>
                </div>
              </div>

              <div>
                <label for="email" class="block text-sm font-medium text-black">
                  {{ $t('auth.emailAddress') }}
                </label>
                <div class="mt-2">
                  <Input
                    v-model="values.email"
                    @blur="touched.email = true; validate('email')"
                    @update:model-value="edit('email')"
                    :aria-invalid="Boolean(errors.email)"
                    :aria-describedby="errors.email ? 'email-error' : undefined"
                    :class="errors.email ? 'border-red-600 bg-red-50 focus:border-red-600 focus-visible:ring-red-600' : ''"
                    id="email"
                    type="email"
                    name="email"
                    :disabled="isSubmitting"
                    required
                    autocomplete="email"
                    :placeholder="$t('auth.emailPlaceholder')"
                    class="block h-12 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 text-black placeholder:text-black/35 focus:border-black focus:bg-white focus:outline-none"
                  />
                  <p v-if="errors.email" id="email-error" class="mt-2 text-sm text-red-700" aria-live="polite">{{ errors.email }}</p>
                </div>
              </div>

              <div>
                <label for="password" class="block text-sm font-medium text-black">
                  {{ $t('auth.password') }}
                </label>
                <div class="mt-2">
                  <PasswordInput
                    v-model="values.password"
                    @blur="touched.password = true; validate('password')"
                    @update:model-value="edit('password')"
                    :aria-invalid="Boolean(errors.password)"
                    :aria-describedby="errors.password ? 'password-error' : 'password-hint'"
                    :class="errors.password ? 'border-red-600 bg-red-50 focus:border-red-600 focus-visible:ring-red-600' : ''"
                    id="password"
                    name="password"
                    :disabled="isSubmitting"
                    required
                    autocomplete="new-password"
                    :placeholder="$t('auth.createPasswordPlaceholder')"
                    class="block h-12 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 pr-12 text-black placeholder:text-black/35 focus:border-black focus:bg-white focus:outline-none"
                  />
                  <p v-if="errors.password" id="password-error" class="mt-2 text-sm text-red-700" aria-live="polite">{{ errors.password }}</p>
                  <p v-else id="password-hint" class="mt-2 text-sm text-black/60">{{ $t('auth.passwordHint') }}</p>
                </div>
              </div>

              <div>
                <label for="confirmPassword" class="block text-sm font-medium text-black">
                  {{ $t('auth.confirmPassword') }}
                </label>
                <div class="mt-2">
                  <PasswordInput
                    v-model="values.confirmPassword"
                    @blur="touched.confirmPassword = true; validate('confirmPassword')"
                    @update:model-value="edit('confirmPassword')"
                    :aria-invalid="Boolean(errors.confirmPassword)"
                    :aria-describedby="errors.confirmPassword ? 'confirmPassword-error' : undefined"
                    :class="errors.confirmPassword ? 'border-red-600 bg-red-50 focus:border-red-600 focus-visible:ring-red-600' : ''"
                    id="confirmPassword"
                    name="confirmPassword"
                    :disabled="isSubmitting"
                    required
                    autocomplete="new-password"
                    :placeholder="$t('auth.repeatPasswordPlaceholder')"
                    class="block h-12 w-full rounded-2xl border border-black/10 bg-neutral-100 px-4 pr-12 text-black placeholder:text-black/35 focus:border-black focus:bg-white focus:outline-none"
                  />
                  <p v-if="errors.confirmPassword" id="confirmPassword-error" class="mt-2 text-sm text-red-700" aria-live="polite">{{ errors.confirmPassword }}</p>
                </div>
              </div>

              <div class="pt-2">
                <Button
                  type="submit"
                  :disabled="isSubmitting"
                  class="flex h-12 w-full items-center justify-center rounded-full bg-black px-5 text-sm font-medium text-white transition hover:bg-black/90"
                >
                  <LoaderCircle v-if="isSubmitting" class="mr-2 h-4 w-4 motion-safe:animate-spin" aria-hidden="true" />
                  {{ $t(isSubmitting ? 'auth.creatingAccount' : 'auth.createAccount') }}
                </Button>
              </div>


              <p role="status" class="sr-only">{{ isSubmitting ? $t('auth.creatingAccount') : '' }}</p>
            </form>

            <div class="mt-6 text-sm text-black/55">
              {{ $t('auth.alreadyHaveAccount') }}
              <RouterLink
                :to="localePath('/login')"
                class="font-medium text-black transition hover:text-black/70"
              >
                {{ $t('navigation.signIn') }}
              </RouterLink>
            </div>
          </div>
        </section>

        <section class="flex w-full items-center bg-neutral-100 px-6 py-10 sm:px-10 lg:w-[52%] lg:px-12 xl:px-16">
          <div class="max-w-xl">
            <p class="text-[11px] uppercase tracking-[0.24em] text-black/40">
              {{ $t('auth.joinEyebrow') }}
            </p>

            <h2 class="mt-4 text-4xl font-semibold tracking-tight text-black sm:text-5xl xl:text-6xl">
              {{ $t('auth.joinTitleLine1') }}
              <br />
              {{ $t('auth.joinTitleLine2') }}
            </h2>

            <p class="mt-5 max-w-lg text-sm leading-7 text-black/65 sm:text-base">
              {{ $t('auth.joinDescription') }}
            </p>
          </div>
        </section>
      </div>
    </div>
  </div>
</template>
