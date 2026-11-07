export interface UserDirectoryItemDto {
    id: string;
    fullName: string;
}

export interface UserDirectorySearchResponseDto {
    items: UserDirectoryItemDto[];
    page: number;
    pageSize: number;
    totalCount: number;
}