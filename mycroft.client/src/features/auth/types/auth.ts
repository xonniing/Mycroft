export interface LoginRequest {
    email: string;
    password: string;
}

export interface OtpChallengeResponse {
    challengeId: string;
}

export interface VerifyOtpRequest {
    challengeId: string;
    code: string;
}

export interface ResendOtpRequest {
    challengeId: string;
}

export interface AuthenticationResponse {
    accessToken: string;
}

export type AuthFlowStage = 'credentials' | 'otp' | 'authenticated';