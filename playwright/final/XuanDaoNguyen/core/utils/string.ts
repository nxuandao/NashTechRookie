export class StringUtils {
    static generateRandomEmail(email: string): string {
        const emailParts = email.split('@');
        if (emailParts.length !== 2) {
            throw new Error(`Invalid email format:${email}`);
        }
        const [emailName, domain] = emailParts;
        const dateTime = new Date().toISOString().replace(/[-:.TZ]/g, '');
        return `${emailName}+ ${dateTime} @${domain}`;
    }
}