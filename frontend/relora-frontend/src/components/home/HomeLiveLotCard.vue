<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import { useI18n } from 'vue-i18n'

import { useLocalePath } from '@/composables/useLocalePath'
import { formatPrice, formatTimeLeft, secondsLeft } from '@/app/helpers/homeHelpers'
import type { HomeLiveLot } from '@/types/home'

// live auction card, same look as the new in card
const props = defineProps<{
  lot: HomeLiveLot
  now: number
}>()

const { locale } = useI18n()
const localePath = useLocalePath()

const link = computed(() => {
  return props.lot.isDemo ? localePath('/catalog') : localePath(`/lots/${props.lot.lotId}`)
})

const price = computed(() => formatPrice(props.lot.currentPrice, props.lot.currency, locale.value))
const seconds = computed(() => secondsLeft(props.lot.endsAt, props.now))
const isEnded = computed(() => !props.lot.isDemo && seconds.value === 0)
const isClosingSoon = computed(() => !isEnded.value && seconds.value < 3600)

// "2d 20h" when more than a day is left, otherwise "04:12:37"
const timeLeft = computed(() => {
  const days = Math.floor(seconds.value / 86400)

  if (days > 0) {
    const hours = Math.floor((seconds.value % 86400) / 3600)
    return `${days}d ${hours}h`
  }

  return formatTimeLeft(props.lot.endsAt, props.now)
})
</script>

<template>
  <RouterLink
    :to="link"
    class="live-card group block min-w-0 focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-[var(--auction-accent)]"
  >
    <article>
      <div class="live-card-media relative aspect-[4/5] overflow-hidden rounded-[6px] bg-[#efefec] dark:bg-neutral-900">
        <img
          v-if="lot.imageUrl"
          :src="lot.imageUrl"
          :alt="`${lot.brand} ${lot.title}`"
          loading="lazy"
          decoding="async"
          class="live-card-image h-full w-full object-cover transition duration-700 ease-[cubic-bezier(0.22,1,0.36,1)] group-hover:scale-[1.04]"
        />

        <span
          v-if="isClosingSoon"
          class="absolute left-3 top-3 inline-flex items-center gap-2 bg-white px-2.5 py-1.5 text-[10px] uppercase tracking-[0.14em] text-[#111111]"
        >
          <span class="h-1.5 w-1.5 rounded-full bg-[var(--auction-accent)]" />
          {{ $t('home.liveAuctions.closingSoon') }}
        </span>
      </div>

      <div class="pt-4">
        <div class="flex items-center justify-between gap-3 text-[10px] uppercase tracking-[0.14em] text-foreground/55">
          <span class="truncate">{{ lot.brand }}</span>
          <span class="shrink-0 transition-transform duration-500 group-hover:rotate-45" aria-hidden="true">↗</span>
        </div>

        <!-- always 2 lines high so all cards are even -->
        <h3 class="mt-2 line-clamp-2 min-h-[2.5em] text-base font-medium leading-tight tracking-[-0.02em] text-foreground">
          {{ lot.title }}
        </h3>

        <div class="mt-3 flex items-end justify-between gap-3 border-t border-foreground/10 pt-3">
          <p class="font-semibold tabular-nums tracking-[-0.02em] text-foreground">
            {{ price }}
          </p>
          <p
            class="truncate text-sm tabular-nums"
            :class="isClosingSoon ? 'text-[var(--auction-accent)]' : 'text-foreground/70'"
          >
            {{ isEnded ? $t('home.liveHero.ended') : $t('home.liveHero.endsIn', { time: timeLeft }) }}
          </p>
        </div>
      </div>
    </article>
  </RouterLink>
</template>
