// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  compatibilityDate: '2024-04-03',
  devtools: { enabled: true },
  sourcemap: {
    server: true,
    client: true
  },
  runtimeConfig: {
    // Server-side only variables - nothing here yet    
    public: {
      // Client-side variables
      apiBaseUrl: process.env.API_URL || 'https://api.feast.itb2203.tautar.ee/api'
    },
  },
  modules: [
    '@nuxt/ui',
    '@pinia/nuxt',
    '@nuxtjs/tailwindcss',
    '@vueuse/nuxt',
    'nuxt-auth-utils'
  ],
  tailwindcss: {
    cssPath: ['~/assets/css/tailwind.css', { injectPosition: "first" }],
    configPath: 'tailwind.config',
    exposeConfig: {
      level: 2
    },
    config: {
      theme: {
        extend: {
          fontFamily: {
            urbanist: ['Urbanist', "sans-serif"],
          },
          colors:  {
            fGreen:{
              50: '#f2fde8',
              100: '#e2fbcc',
              200: '#c5f6a0',
              300: '#a0ee68',
              400: '#7ee13a',
              500: '#5ec71b',
              600: '#459f11',
              700: '#377912',
              800: '#2f6014',
              900: '#295116',
              950: '#143307',  // original
            },
            // 2nd brand color is tailwind "amber"
            fLightBrown: '#996a4d',
            fDarkBrown: '#593e2d',
            fDarkText: '#1c1917',
            fLightText: '#fafaf9',
            fWhite: '#ffffff'
          }
        }
      }
    },
    viewer: true,
  },
  colorMode: {
    preference: 'light'
  }
})