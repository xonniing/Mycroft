export interface RegistrationRequest {
    fullName: string;
    email: string;
    password: string;
}

export type RegistrationResult = 'created' | 'emailAlreadyRegistered';