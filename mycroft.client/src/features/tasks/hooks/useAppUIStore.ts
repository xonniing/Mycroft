import { create } from 'zustand'

interface AppUIStore {
    isCreateTaskModalOpen: boolean
    openCreateTaskModal: () => void
    closeCreateTaskModal: () => void
}

/** Stores the visibility state for the global create-task modal. */
export const useAppUIStore = create<AppUIStore>((set) => ({
    isCreateTaskModalOpen: false,
    openCreateTaskModal: () => set({ isCreateTaskModalOpen: true }),
    closeCreateTaskModal: () => set({ isCreateTaskModalOpen: false }),
}))