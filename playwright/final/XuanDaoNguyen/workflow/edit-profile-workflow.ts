import { CSVHelper } from "../core/utils/csv";
import { EditUserData } from "../data-object/ui/edit-user-data";
import { HomePage } from "../page-object/home-page";
import { LoginPage } from "../page-object/login-page";
import { ProfilePage } from "../page-object/profile-page";
import { EditProfilePage } from "../page-object/edit-profile-page";
import { LoginWorkflow } from "./login-workflow";

export class EditProfileWorkflow {
    static async updateUserName( homePage: HomePage, loginPage: LoginPage, profilePage: ProfilePage, editProfilePage: EditProfilePage) {
        
        const updateUser = CSVHelper.readCSVFile( "edit-user-data.csv" )[0] as EditUserData;
        const newUsername = `${updateUser.username}_${Date.now() .toString() .slice(-4)}`;

        await LoginWorkflow.login( homePage, loginPage );
        await homePage.OpenProfilePage();
        await profilePage.OpenEditProfile();
        await editProfilePage.IsEditProfilePageIsDisplay();
        await editProfilePage.editUserName( newUsername );
        await editProfilePage.IsEditProfilePageIsDisplay();
        
        const expectedFullName = await editProfilePage.getFullName();

        return { newUsername, expectedFullName };
    }
}