<script setup lang="ts">
import { ref } from 'vue'
import { Eye, EyeOff } from 'lucide-vue-next'
import Input from '@/components/ui/input/Input.vue'

defineOptions({ inheritAttrs: false })

const model = defineModel<string>({ default: '' })
const visible = ref(false)
</script>

<template>
  <div class="relative">
    <Input v-bind="$attrs" v-model="model" :type="visible ? 'text' : 'password'" />
    <button
      type="button"
      class="absolute inset-y-0 right-0 flex w-12 items-center justify-center text-black/45 transition hover:text-black"
      :aria-label="$t(visible ? 'auth.hidePassword' : 'auth.showPassword')"
      :aria-pressed="visible"
      @click="visible = !visible"
    >
      <EyeOff v-if="visible" class="h-5 w-5" />
      <Eye v-else class="h-5 w-5" />
    </button>
  </div>
</template>
