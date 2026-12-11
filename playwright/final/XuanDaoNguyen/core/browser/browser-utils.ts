import { BrowserManagement } from "./browser-management";

export class BrowserUtils {

    static async navigateTo(url: string): Promise<void> {
        const page = BrowserManagement.getCurrentPage();
        await page.goto(url);
    }

    static async waitForTimeout(timeout: number): Promise<void> {
        const page = BrowserManagement.getCurrentPage();
        await page.waitForTimeout(timeout);
    }

    static async reloadPage(): Promise<void> {
        await BrowserManagement.page.reload();
    }
}