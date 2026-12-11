import { APIResponse } from "@playwright/test";
import { BrowserManagement } from "../browser/browser-management";

interface ApiOptions {
    params?: Record<string, string | number | boolean>;
    headers?: Record<string, string>;
    data?: Record<string, unknown> | string;
}

export class APIUtils {
    private static buildUrl(url: string, params?: Record<string, string | number | boolean>): string {
        const query = params
            ? new URLSearchParams(
                Object.entries(params).map(([key, value]) => [key, String(value)])
            ).toString()
            : "";

        return query ? `${url}?${query}` : url;
    }

    private static async validateResponse(response: APIResponse, method: string, url: string): Promise<APIResponse> {
        if (!response.ok()) {
            const body = await response.text().catch(() => "<không đọc được response body>");
            throw new Error(
                `API ${method} ${url} thất bại với status ${response.status()} ${response.statusText()}\n` +
                `Response body: ${body}`
            );
        }
        return response;
    }

    static async get(url: string, option?: ApiOptions): Promise<APIResponse> {
        const fullUrl = this.buildUrl(url, option?.params);
        const response = await BrowserManagement.getCurrentRequest().get(fullUrl, {
            headers: option?.headers,
        });
        return this.validateResponse(response, "GET", fullUrl);
    }

    static async post(url: string, option?: ApiOptions): Promise<APIResponse> {
        const fullUrl = this.buildUrl(url, option?.params);
        const response = await BrowserManagement.getCurrentRequest().post(fullUrl, {
            headers: option?.headers,
            data: option?.data,
        });
        return this.validateResponse(response, "POST", fullUrl);
    }

    static async delete(url: string, option?: ApiOptions): Promise<APIResponse> {
        const fullUrl = this.buildUrl(url, option?.params);
        const response = await BrowserManagement.getCurrentRequest().delete(fullUrl, {
            headers: option?.headers,
            data: option?.data,
        });
        return this.validateResponse(response, "DELETE", fullUrl);
    }

    static async put(url: string, option?: ApiOptions): Promise<APIResponse> {
        const fullUrl = this.buildUrl(url, option?.params);
        const response = await BrowserManagement.getCurrentRequest().put(fullUrl, {
            headers: option?.headers,
            data: option?.data,
        });
        return this.validateResponse(response, "PUT", fullUrl);
    }
}