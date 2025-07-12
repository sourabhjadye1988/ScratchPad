import { Routes } from '@angular/router';
import { About } from './about/about';
import { Home } from './home/home';
import { PartyMaster } from './master-setup/party-master/party-master';
import { DryRun } from './dry-run/dry-run';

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
    },
    {
        path:'dryrun',
        component: DryRun
    }
];
