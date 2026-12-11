import { API_BASE_URL } from "../constant/url";
import { APIUtils } from "../core/api/api";
import { BaseApiService } from "./base-api-service";

export class UserService extends BaseApiService {
    static async getCurrentUser() {
        const response = await APIUtils.get(
            `${API_BASE_URL}/me`,
            {
                headers: this.getHeaders()
            }
        );
        return await response.json();
    }

    static async getCurrentUserName(): Promise<string> {
        const user = await this.getCurrentUser();
        return user.username;
    }
}