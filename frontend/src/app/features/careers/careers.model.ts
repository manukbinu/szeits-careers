import { EmploymentType, WorkMode } from '../../core/models/enums';
import { VacancySkill } from '../vacancies/vacancy.model';

export interface PublicVacancyListItem {
  slug: string;
  title: string;
  departmentName: string;
  employmentType: EmploymentType;
  workMode: WorkMode;
  location: string | null;
  postedAt: string | null;
}

export interface PublicVacancyDetail {
  slug: string;
  title: string;
  departmentName: string;
  description: string;
  responsibilities: string | null;
  requirements: string | null;
  employmentType: EmploymentType;
  workMode: WorkMode;
  minExperienceYears: number | null;
  maxExperienceYears: number | null;
  location: string | null;
  countryName: string | null;
  minSalary: number | null;
  maxSalary: number | null;
  salaryCurrency: string | null;
  closingDate: string | null;
  requiredSkills: VacancySkill[];
}

export interface PublicDepartment {
  id: number;
  name: string;
}

export interface PublicVacancyFilter {
  departmentId?: number;
  employmentType?: EmploymentType;
  workMode?: WorkMode;
  location?: string;
}
