import { Component } from '@angular/core';
import { RuleService } from '../../../services/rule.service';
import { ActivatedRoute, Router } from '@angular/router';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-definition.grid',
  imports: [ MatGridListModule, MatCardModule, MatChipsModule, MatProgressBarModule ],
  templateUrl: './definition.grid.html',
  styleUrl: './definition.grid.css',
})
export class DefinitionGrid {
  title: string = "Component Rules";
  rules: Rule[] = [];

  constructor(
    private ruleService: RuleService, 
    private route: ActivatedRoute,
    private router: Router) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      let page = Number(params.get('page'));
      let size = Number(params.get('size'));
      let search = params.get('search');

      if(page < 1) {
        page = 1;
      }

      if(size < 1) {
        size = 10;
      }

      this.loadRules(page, size, search);
    })
  }

  loadRules(page: number, size: number, search: string | null) : void {
    this.ruleService.getAll(page, size, search).subscribe({
      next: (result: Rule[]) => {
        this.rules = result;
      },
      error: (err: any) => {
        console.log('Cannot get component rules:', JSON.stringify(err));
      }
    })
  }

  goToItems(id: number) {
    this.router.navigate(['/rules', id]);
  }
}