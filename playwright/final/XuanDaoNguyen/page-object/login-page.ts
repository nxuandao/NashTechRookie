import { Element } from '../core/element/element';

export class LoginPage {
    private txtEmail: Element;
    private txtPassword: Element;
    private btnLogin: Element;
    private isLoginPage: Element;

    constructor() {
        this.txtEmail = new Element("//input[@type = 'email']");
        this.txtPassword = new Element("//input[@type = 'password']");
        this.btnLogin = new Element("//button[@value = 'Login']");
        this.isLoginPage = new Element("//h1[text()='Login']");
    }
    async login(email: string, password: string): Promise<void> {
        await this.txtEmail.enter(email);
        await this.txtPassword.enter(password);
        await this.btnLogin.click();
    }

    async VerifyLoginPage() {
        await this.isLoginPage.verifyElementIsVisible();
    }

}