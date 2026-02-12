export type PantryItem = {
    id: number
    title: string
    quantity:string
    unit: Unit | null
}

export enum Unit {
    tk,
    tl,
    sl,
    ml,
    dl,
    l,
    g,
    kg,
}