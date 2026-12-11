import { APIRequestContext, Browser, BrowserContext, Page } from "@playwright/test";

export class BrowserManagement {
    static browser: Browser;
    static browserContext: BrowserContext;
    static page: Page;
    static request: APIRequestContext;

    static initializeBrowser(browser: Browser, browserContext: BrowserContext, page: Page, request: APIRequestContext) {
        BrowserManagement.browser = browser;
        BrowserManagement.browserContext = browserContext;
        BrowserManagement.page = page;
        BrowserManagement.request = request;
    }

    static setCurrentContext(browserContext: BrowserContext): void {
        BrowserManagement.browserContext = browserContext;
    }

    static setCurrentPage(page: Page): void {
        BrowserManagement.page = page;
    }

    static getCurrentPage(): Page {
        return this.page;
    }

    static async switchToTab(index: number): Promise<void> {
        await this.browserContext.waitForEvent(`page`, { timeout: 30000 });
        const allPages = this.browserContext.pages();
        if (index < 0 || index - 1 >= allPages.length) {
            throw new Error(`Tab index ${index} is out of range. There is only ${allPages.length}`);
        }
        this.setCurrentPage(allPages[index - 1]);
        await allPages[index - 1].bringToFront();
    }

    static async resetContextAndOpenNeqPage(): Promise<void> {
        await this.browserContext.close();
        const newContext = await this.browser.newContext();
        this.setCurrentContext(newContext);
        const newPage = await newContext.newPage();
        this.setCurrentPage(newPage);
    }

    static getCurrentRequest(): APIRequestContext {
        return this.request;
    }
}