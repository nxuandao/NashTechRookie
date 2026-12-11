import { expect, Locator } from '@playwright/test';
import { BrowserManagement } from '../browser/browser-management';


export class Element {
    locator: string;

    constructor(locator: string) {
        this.locator = locator;
    }

    async doesElementHaveText(expectedText: string): Promise<void> {
        await expect(BrowserManagement.page.locator(this.locator)).toHaveText(expectedText);
    }

    async doesElementContainText(expectedText: string): Promise<void> {
        await expect(BrowserManagement.page.locator(this.locator)).toContainText(expectedText);
    }

    async click(timeout = 10000): Promise<void> {
        await BrowserManagement.page.locator(this.locator).click({ timeout: timeout });
    }
    async enter(text: string, timeout = 10000): Promise<void> {
        await BrowserManagement.page.locator(this.locator).fill(text, { timeout: timeout });
    }

    async selectOption(option: string, timeout = 10000): Promise<void> {
        await BrowserManagement.page.locator(this.locator).selectOption(option, { timeout: timeout });
    }

    async waitForElement(options?: Parameters<Locator['waitFor']>[0]): Promise<void> {
        await BrowserManagement.page.locator(this.locator).waitFor(options);
    }

    async getText(): Promise<string | null> {
        let text = await BrowserManagement.page.locator(this.locator).textContent();
        return text ? text.trim() : null;
    }

    async hover() {
        await BrowserManagement.page.locator(this.locator).hover();
    }

    async count(): Promise<number> {
        return await BrowserManagement.page.locator(this.locator).count();
    }

    async verifyElementIsVisible(timeout: number = 10000): Promise<void> {
        await expect(BrowserManagement.page.locator(this.locator)).toBeVisible({ timeout: timeout });
    }

    async getAttribute(attributeName: string): Promise<string | null> {
        let value = await BrowserManagement.page.locator(this.locator).getAttribute(attributeName);
        return value ? value.trim() : null;
    }

    async verifyElementIsEnabled() {
        await expect(BrowserManagement.page.locator(this.locator)).toBeEnabled();
    }


}