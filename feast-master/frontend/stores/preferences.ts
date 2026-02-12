import type { Preference } from "~/types/preference";

export const usePreferencesStore = defineStore('preferences', () => {
    const preferences = ref<Preference[]>([
        { id: 1, value:'vegan' , label:'vegan'},
        { id: 2, value:'vegetarian' , label:'taimetoit'},
        { id: 3, value:'noLactose' , label:'laktoosivaba'},
        { id: 4, value:'noGluten' , label:'gluteenivaba'},
        { id: 5, value:'noFish' , label:'ilma kalata'},
        { id: 6, value:'noSeafood' , label:'ilma mereandideta'},
        { id: 7, value:'noCitrus' , label:'ilma tsitruselisteta'},
        { id: 8, value:'noNuts' , label:'ilma pähkliteta'},
        { id: 9, value:'noDairy' , label:'ilma piimatoodeteta'},
        { id: 10, value:'noWheat' , label:'ilma nisuta'},
        { id: 11, value:'noSoy' , label:'ilma sojata'}
    ]);

    return {preferences};
});