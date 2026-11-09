export interface TrashTaskDto {
    id: string;
    title: string;
    deletedAt: string;
}

export interface TaskTrashListResponse {
    items: TrashTaskDto[];
}