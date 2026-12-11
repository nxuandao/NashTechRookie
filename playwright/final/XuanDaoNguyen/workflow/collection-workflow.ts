import { CollectionService } from "../services/collection-service";

export class CollectionWorkflow {
    
    static async createCollectionWith3Photos() {
        return await CollectionService.createCollectionWithPhotos(3);
    }

    static async deleteCollection(collectionId: string) {
        await CollectionService.deleteCollection(collectionId);
    }
}