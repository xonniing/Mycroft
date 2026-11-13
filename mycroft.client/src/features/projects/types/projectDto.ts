export interface ProjectDto {
    id: string;
    name: string;
}

export interface CreateProjectRequest {
    name: string;
}

export interface UpdateProjectRequest {
    name: string;
}

export interface CreateProjectResponse {
    id: string;
}