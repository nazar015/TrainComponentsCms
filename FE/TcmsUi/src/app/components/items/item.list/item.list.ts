import { Component } from '@angular/core';
import { RuleService } from '../../../services/rule.service';
import { ItemService } from '../../../services/item.service';
import { ActivatedRoute } from '@angular/router';
import { MatSortModule, Sort } from '@angular/material/sort';

@Component({
  selector: 'app-item.list',
  imports: [ MatSortModule ],
  templateUrl: './item.list.html',
  styleUrl: './item.list.css',
})
export class ItemList {
  title: string = 'Definition with Added Items';
  rule: any;
  items: Item[] = [];
  isQuantityAssignable: boolean = false;

  constructor(
    private ruleService: RuleService, 
    private itemService: ItemService,
    private route: ActivatedRoute) {}
  
    ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      let page = Number(params.get('page'));
      let size = Number(params.get('size'));
      let ruleId = Number(params.get('ruleId'));

      if(page < 1) {
        page = 1;
      }

      if(size < 1) {
        size = 10;
      }

      this.loadRule(ruleId);
      this.loadItems(page, size, ruleId);
    })
  }

  loadRule(id: number) {
    this.ruleService.get(id).subscribe({
      next: (result: Rule) => {
        this.rule = result;
        this.isQuantityAssignable = result.isQuantityAssignable;
      },
      error: (err: any) => {
        console.log(`Cannot get a component rule with id ${id}`);
      }
    });
  }

  loadItems(page: number, size: number, ruleId: number) {
    this.itemService.getAll(page, size, ruleId).subscribe((result: Item[]) => {
      this.items = result;
    });
  }
}
