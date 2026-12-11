export abstract class BaseApiService {

    protected static getHeaders(): Record<string, string> {
        const accessToken = process.env.UNSPLASH_ACCESS_TOKEN;
        if (!accessToken) {
            throw new Error("Set the UNSPLASH_ACCESS_TOKEN environment variable before running API tests.");
        }

        return {
            Authorization: `Bearer ${accessToken}`,
            "Content-Type": "application/json"
        };
    }
}