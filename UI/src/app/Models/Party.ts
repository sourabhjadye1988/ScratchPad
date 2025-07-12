
export interface Party
{
    id: number | null;
    name: NameDetails; 
    dateOfBirth: Date;
    address:AddressDetails;
    contact:ContactDetails;
    type:PartyType | null;

}
export interface NameDetails {
    firstName:string | null;
    lastName:string | null;
}
export interface AddressDetails {
    Street:string;
    City:string;
    State:string;
    PostalCode:string;
    Country:string;
}
export interface ContactDetails{
    PrimaryMobileNumber: string;
    AlternateMobileNumber: string;
    Email:string;
}
export enum PartyType{
    Owner,
    AgentOrBroker,
    Tenent
}