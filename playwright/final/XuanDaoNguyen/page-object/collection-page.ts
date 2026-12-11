import { expect } from '@playwright/test';
import { Element } from '../core/element/element';

export class CollectionPage {
    private images: Element;
    private numberImages: Element;

    constructor() {
        this.images = new Element("//div[contains(@class, 'sections-')]//a[@itemprop='contentUrl']");
        this.numberImages = new Element("//span[text()='3 images']");
    }

    async getImageCount(): Promise<number> {
        return await this.images.count();
    }

    async verifyImageCount(expectedCount: number): Promise<void> {
        expect( await this.getImageCount() ).toBe(expectedCount);
    }

    getImage(index: number): Element {
        return new Element(
            `(//div[contains(@class, 'sections-')]//a[@itemprop='contentUrl'])[${index + 1}]`
        );
    }

    getImage1(): Element { return this.getImage(0); }

    getImage2(): Element { return this.getImage(1); }

    getImage3(): Element { return this.getImage(2); }

    async VerifyImageIsDisplay(): Promise<void> {
        await this.getImage1().verifyElementIsVisible();
        await this.getImage2().verifyElementIsVisible();
        await this.getImage3().verifyElementIsVisible();

    }

    async VerifyNumberImages() {
        await this.numberImages.verifyElementIsVisible();
    }
}