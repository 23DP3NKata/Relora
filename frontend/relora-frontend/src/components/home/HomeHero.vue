<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import gsap from 'gsap'

import { useLocalePath } from '@/composables/useLocalePath'

// homepage hero: one photo with a link to the men catalog
const localePath = useLocalePath()
const hero = ref<HTMLElement | null>(null)

let mm: gsap.MatchMedia | undefined

onMounted(() => {
  if (!hero.value) return

  mm = gsap.matchMedia(hero.value)

  mm.add('(prefers-reduced-motion: no-preference)', () => {
    gsap.from('.hero-image', { scale: 1.08, duration: 1.8, ease: 'expo.out' })
    gsap.from('.hero-line-inner', { yPercent: 110, duration: 1.3, ease: 'expo.out', stagger: 0.12, delay: 0.2 })
    gsap.from('.hero-button', { y: 20, autoAlpha: 0, duration: 1, ease: 'expo.out', delay: 0.6 })
  })
})

onBeforeUnmount(() => {
  mm?.revert()
})
</script>

<template>
  <!-- full width, goes out of the page container -->
  <section
    ref="hero"
    class="relative left-1/2 -mt-6 w-screen -translate-x-1/2 overflow-hidden"
    aria-labelledby="home-hero-title"
  >
    <RouterLink
      :to="localePath('/men')"
      class="relative block h-[clamp(480px,78svh,820px)] bg-[#e9e2d8]"
    >
      <img
        src="/hero/hero-men.webp"
        alt=""
        fetchpriority="high"
        decoding="async"
        class="hero-image absolute inset-0 h-full w-full object-cover object-[72%_center]"
      />

      <!-- dark side for the text -->
      <div class="absolute inset-0 bg-gradient-to-r from-black via-black/75 via-30% to-transparent to-75%" />
      <div class="absolute inset-0 bg-gradient-to-t from-black/40 via-transparent to-transparent sm:hidden" />

      <div class="relative flex h-full flex-col justify-end px-4 pb-12 sm:px-8 lg:px-[8%] sm:pb-16 lg:pb-20">
        <h1
          id="home-hero-title"
          class="text-[clamp(2.2rem,5vw,4.25rem)] font-semibold uppercase leading-[0.92] tracking-[-0.04em] text-white"
        >
          <span class="block overflow-hidden pb-[0.04em]">
            <span class="hero-line-inner block">{{ $t('home.hero.titleLine1') }}</span>
          </span>
          <span class="block overflow-hidden pb-[0.04em]">
            <span class="hero-line-inner block">{{ $t('home.hero.titleLine2') }}</span>
          </span>
        </h1>

        <span
          class="hero-button mt-6 inline-flex w-fit rounded-full bg-white px-6 py-3 text-sm font-medium text-[#111111] transition-colors duration-300 hover:bg-[#111111] hover:text-white"
        >
          {{ $t('home.hero.button') }}
        </span>
      </div>
    </RouterLink>
  </section>
</template>
