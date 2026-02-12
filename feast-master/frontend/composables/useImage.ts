export const useImage = (path: string): string => {
    const baseURL = "https://www.tud.ttu.ee/web/emlohm/feast-images/";
    return `${baseURL}${path}.webp`; 
};
