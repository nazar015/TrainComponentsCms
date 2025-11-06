import { Routes } from '@angular/router';
import { ItemList } from './components/items/item.list/item.list';
import { DefinitionGrid } from './components/definitions/definition.grid/definition.grid';

export const routes: Routes = [
    { path: 'definitions/', component: DefinitionGrid },
    { path: 'definitions/:id', component: ItemList },
];
