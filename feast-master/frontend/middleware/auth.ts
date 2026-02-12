export default defineNuxtRouteMiddleware((to, from) => {
    if (to.path !== '/' && !useAuthStore().getUser.value) {
        return navigateTo('/', { redirectCode: 401 })
    }
})