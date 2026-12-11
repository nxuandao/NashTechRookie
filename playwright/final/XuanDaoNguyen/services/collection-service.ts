import { CollectionData } from './../data-object/api/collection-data';
import { API_BASE_URL } from "../constant/url";
import { APIUtils } from "../core/api/api";
import { BaseApiService } from "./base-api-service";
import { PhotoService } from "./photo-service";

export class CollectionService extends BaseApiService {
    static async createCollection(collectionName: string): Promise<string> {
        const response = await APIUtils.post(
            `${API_BASE_URL}/collections`,
            {
                headers: this.getHeaders(),
                data: {
                    title: collectionName
                }
            }
        );
        const collection = await response.json();
        return collection.id;
    }

    static async createCollectionWithPhotos(photoCount: number = 3): Promise<CollectionData> {
        const collectionName = `Collection-${Date.now()}`;
        const collectionId = await this.createCollection(collectionName);
        const photoIds = await this.addRandomPhotoToCollection(collectionId, photoCount);
        return { collectionId, collectionName, photoIds };
    }

    static async deleteCollection(collectionId: string): Promise<void> {
        await APIUtils.delete(
            `${API_BASE_URL}/collections/${collectionId}`,
            {
                headers: this.getHeaders()
            }
        );
    }

    static async addPhotoToCollection(collectionId: string, photoId: string): Promise<void> {
        await APIUtils.post(
            `${API_BASE_URL}/collections/${collectionId}/add`,
            {
                headers: this.getHeaders(),
                data: {
                    photo_id: photoId
                }
            }
        );
    }

    static async removePhotoFromCollection(collectionId: string, photoId: string): Promise<void> {
        await APIUtils.delete(
            `${API_BASE_URL}/collections/${collectionId}/remove`,
            {
                headers: this.getHeaders(),
                data: {
                    photo_id: photoId
                }
            }
        );
    }

    static async getCollectionPhotos(collectionId: string): Promise<any[]> {
        const response = await APIUtils.get(
            `${API_BASE_URL}/collections/${collectionId}/photos`,
            {
                headers: this.getHeaders()
            }
        );
        return await response.json();
    }

    static async clearCollection(collectionId: string, maxIterations: number = 10): Promise<void> {
        for (let i = 0; i < maxIterations; i++) {
            const photos = await this.getCollectionPhotos(collectionId);
            if (photos.length === 0) {
                return;
            }
            for (const photo of photos) {
                await this.removePhotoFromCollection(collectionId, photo.id);
            }
        }
        const remainingPhotos = await this.getCollectionPhotos(collectionId);
        if (remainingPhotos.length > 0) {
            throw new Error(`${remainingPhotos.length}`);
        }
    }

    static async addRandomPhotoToCollection(collectionId: string, count: number = 1): Promise<string[]> {
        const photoIds = await PhotoService.getRandomPhotoIds(count);
        for (const photoId of photoIds) {
            await this.addPhotoToCollection(collectionId, photoId);
        }
        return photoIds;
    }


}