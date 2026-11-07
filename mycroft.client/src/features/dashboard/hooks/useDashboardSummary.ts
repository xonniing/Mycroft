import { useEffect, useState } from 'react';
import { useAuthSession } from '../../../shared/auth/AuthSessionContext';
import { dashboardApi } from '../services/dashboardApi';
import type {
    ActivityItemResponse,
    DashboardSummaryResponse,
} from '../types/dashboardDto';

interface DashboardResource<TData> {
    data: TData | null;
    isLoading: boolean;
    error: string | null;
    retry: () => void;
}

interface DashboardSummaryState {
    summary: DashboardResource<DashboardSummaryResponse>;
    activity: DashboardResource<ActivityItemResponse[]>;
}

export function useDashboardSummary(): DashboardSummaryState {
    const { accessToken } = useAuthSession();
    const [summaryData, setSummaryData] = useState<DashboardSummaryResponse | null>(null);
    const [summaryLoading, setSummaryLoading] = useState(true);
    const [summaryError, setSummaryError] = useState<string | null>(null);
    const [summaryRetryCount, setSummaryRetryCount] = useState(0);
    const [activityData, setActivityData] = useState<ActivityItemResponse[] | null>(null);
    const [activityLoading, setActivityLoading] = useState(true);
    const [activityError, setActivityError] = useState<string | null>(null);
    const [activityRetryCount, setActivityRetryCount] = useState(0);

    useEffect(() => {
        if (accessToken === null) {
            setSummaryData(null);
            setSummaryError(null);
            setSummaryLoading(false);
            return;
        }

        const abortController = new AbortController();
        setSummaryLoading(true);
        setSummaryError(null);

        dashboardApi.getSummary(accessToken, abortController.signal)
            .then(setSummaryData)
            .catch((error: unknown) => {
                if (!abortController.signal.aborted) {
                    setSummaryError(error instanceof Error
                        ? error.message
                        : 'No se pudieron cargar los indicadores.');
                }
            })
            .finally(() => {
                if (!abortController.signal.aborted) {
                    setSummaryLoading(false);
                }
            });

        return () => abortController.abort();
    }, [accessToken, summaryRetryCount]);

    useEffect(() => {
        if (accessToken === null) {
            setActivityData(null);
            setActivityError(null);
            setActivityLoading(false);
            return;
        }

        const abortController = new AbortController();
        setActivityLoading(true);
        setActivityError(null);

        dashboardApi.getActivity(accessToken, abortController.signal)
            .then(setActivityData)
            .catch((error: unknown) => {
                if (!abortController.signal.aborted) {
                    setActivityError(error instanceof Error
                        ? error.message
                        : 'No se pudo cargar la actividad.');
                }
            })
            .finally(() => {
                if (!abortController.signal.aborted) {
                    setActivityLoading(false);
                }
            });

        return () => abortController.abort();
    }, [accessToken, activityRetryCount]);

    return {
        summary: {
            data: summaryData,
            isLoading: summaryLoading,
            error: summaryError,
            retry: () => setSummaryRetryCount(count => count + 1),
        },
        activity: {
            data: activityData,
            isLoading: activityLoading,
            error: activityError,
            retry: () => setActivityRetryCount(count => count + 1),
        },
    };
}