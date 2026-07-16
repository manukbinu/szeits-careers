import { Component, effect, inject, input, output, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule, MatAutocompleteSelectedEvent } from '@angular/material/autocomplete';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { debounceTime, switchMap } from 'rxjs';
import { SkillsService } from '../../../features/skills/skills.service';
import { Skill } from '../../../features/skills/skill.model';

export interface SelectedSkill {
  skillId: number;
  skillName: string;
}

/** Autocomplete + chip-list backed by SkillsService.search(), create-on-Enter when no match
 * exists. Used by both vacancy-form (required skills) and candidate profile-form (own skills). */
@Component({
  selector: 'sz-skill-picker',
  imports: [ReactiveFormsModule, MatAutocompleteModule, MatChipsModule, MatFormFieldModule, MatIconModule, MatInputModule],
  templateUrl: './skill-picker.component.html',
})
export class SkillPickerComponent {
  private readonly skillsService = inject(SkillsService);

  readonly label = input('Skills');
  readonly selected = input<SelectedSkill[]>([]);
  readonly selectedChange = output<SelectedSkill[]>();

  protected readonly searchControl = new FormControl('', { nonNullable: true });
  protected readonly options = signal<Skill[]>([]);

  constructor() {
    this.searchControl.valueChanges
      .pipe(
        debounceTime(200),
        switchMap((term) => this.skillsService.search(term)),
      )
      .subscribe((skills) => this.options.set(skills));

    effect(() => {
      // Re-run the search whenever the selection changes so already-picked skills disappear
      // from the dropdown without a full page reload.
      this.skillsService.search(this.searchControl.value).subscribe((skills) => this.options.set(skills));
    });
  }

  protected get availableOptions(): Skill[] {
    const selectedIds = new Set(this.selected().map((s) => s.skillId));
    return this.options().filter((s) => !selectedIds.has(s.id));
  }

  onOptionSelected(event: MatAutocompleteSelectedEvent): void {
    const skill = event.option.value as Skill;
    this.add({ skillId: skill.id, skillName: skill.name });
  }

  createFromInput(): void {
    const name = this.searchControl.value.trim();
    if (!name) return;

    const existing = this.options().find((s) => s.name.toLowerCase() === name.toLowerCase());
    if (existing) {
      this.add({ skillId: existing.id, skillName: existing.name });
      return;
    }

    this.skillsService.create(name).subscribe((skill) => this.add({ skillId: skill.id, skillName: skill.name }));
  }

  remove(skillId: number): void {
    this.selectedChange.emit(this.selected().filter((s) => s.skillId !== skillId));
  }

  private add(skill: SelectedSkill): void {
    if (this.selected().some((s) => s.skillId === skill.skillId)) return;
    this.selectedChange.emit([...this.selected(), skill]);
    this.searchControl.setValue('');
  }
}
