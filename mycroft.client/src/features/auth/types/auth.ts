export interface LoginRequest {
    email: string;
    password: string;
}

export interface AuthenticationResponse {
    accessToken: string;
}

export type AuthFlowStage = 'credentials' | 'authenticated';