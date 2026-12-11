import { API_BASE_URL } from "../constant/url";
import { APIUtils } from "../core/api/api";
import { BaseApiService } from "./base-api-service";
import { PhotoData } from "../data-object/api/photo-data";

export class PhotoService extends BaseApiService {
    static async getRandomPhotoIds(count: number): Promise<string[]> {
        const response = await APIUtils.get(
            `${API_BASE_URL}/photos`,
            {
                params: {
                    page: 1,
                    per_page: 30
                },
                headers: this.getHeaders()
            }
        );
        const photos = await response.json() as PhotoData[];
        const photoIds: string[] = [];
        while (photoIds.length < count) {
            const randomIndex = Math.floor(Math.random() * photos.length);
            const photoId = photos[randomIndex].id;
            if (!photoIds.includes(photoId)) {
                photoIds.push(photoId);
            }
        }
        return photoIds;
    }
}