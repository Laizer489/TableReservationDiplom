export class user_model{
    name: string;
    surname: string;
    patronomic:string;
    phone: string;
    email:string;
    role: number;

    constructor(name,phone,surname,patronomic,email,role){
        this.name = name;
        this.phone = phone;
        this.email = email;
        this.surname = surname;
        this.patronomic = patronomic;
        this.role = role;
    }
}