import { Routes } from '@angular/router';
import { About } from './about/about';
import { Home } from './home/home';
import { PartyMaster } from './master-setup/party-master/party-master';

export const routes: Routes = [
    {
        path: '',
        component: Home
    },
    {
        path: 'about',
        component: About
    },
    {
        path: 'party-master',
        component: PartyMaster
    }
];
