import type { User } from "../user"

export type UserSession = {
    user?: User,
    token?: string
}