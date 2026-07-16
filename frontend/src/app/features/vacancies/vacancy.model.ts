import { EmploymentType, VacancyStatus, WorkMode } from '../../core/models/enums';

export interface VacancySkill {
  skillId: number;
  skillName: string;
  isRequired: boolean;
}

export interface VacancySkillRequest {
  skillId: number;
  isRequired: boolean;
}

export interface Vacancy {
  id: number;
  title: string;
  slug: string;
  departmentId: number;
  departmentName: string;
  description: string;
  responsibilities: string | null;
  requirements: string | null;
  employmentType: EmploymentType;
  workMode: WorkMode;
  minExperienceYears: number | null;
  maxExperienceYears: number | null;
  location: string | null;
  countryId: number | null;
  countryName: string | null;
  minSalary: number | null;
  maxSalary: number | null;
  salaryCurrency: string | null;
  openingsCount: number;
  status: VacancyStatus;
  postedAt: string | null;
  closingDate: string | null;
  requiredSkills: VacancySkill[];
  applicationsCount: number;
}

export interface VacancyListItem {
  id: number;
  title: string;
  slug: string;
  departmentName: string;
  employmentType: EmploymentType;
  workMode: WorkMode;
  status: VacancyStatus;
  openingsCount: number;
  postedAt: string | null;
}

export interface VacancyFormRequest {
  title: string;
  departmentId: number;
  description: string;
  responsibilities: string | null;
  requirements: string | null;
  employmentType: EmploymentType;
  workMode: WorkMode;
  minExperienceYears: number | null;
  maxExperienceYears: number | null;
  location: string | null;
  countryId: number | null;
  minSalary: number | null;
  maxSalary: number | null;
  salaryCurrency: string | null;
  openingsCount: number;
  closingDate: string | null;
  requiredSkills: VacancySkillRequest[];
}

export interface VacancyFilter {
  departmentId?: number;
  status?: VacancyStatus;
  search?: string;
}
