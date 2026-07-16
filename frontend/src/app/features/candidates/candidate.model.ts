export type ResumeParseStatus = 'NotUploaded' | 'Pending' | 'Parsed' | 'Failed' | 'ManuallyReviewed';
export type WorkAuthorizationStatus = 'CitizenOrPermanentResident' | 'WorkVisaRequired' | 'WorkVisaSponsored' | 'Other';
export type ProficiencyLevel = 'Beginner' | 'Intermediate' | 'Advanced' | 'Expert';
export type CandidateStanding = 'Active' | 'Inactive' | 'Blacklisted';

export const WORK_AUTHORIZATION_STATUSES: WorkAuthorizationStatus[] = ['CitizenOrPermanentResident', 'WorkVisaRequired', 'WorkVisaSponsored', 'Other'];
export const PROFICIENCY_LEVELS: ProficiencyLevel[] = ['Beginner', 'Intermediate', 'Advanced', 'Expert'];

export interface Education {
  id?: number;
  institutionName: string;
  degree: string;
  fieldOfStudy: string;
  startDate: string;
  endDate: string | null;
  gradeOrGpa: string | null;
}

export interface Experience {
  id?: number;
  companyName: string;
  jobTitle: string;
  startDate: string;
  endDate: string | null;
  isCurrent: boolean;
  description: string | null;
  location: string | null;
}

export interface Certification {
  id?: number;
  name: string;
  issuingOrganization: string;
  issueDate: string;
  expiryDate: string | null;
  credentialId: string | null;
  credentialUrl: string | null;
}

export interface CandidateLanguage {
  id?: number;
  languageName: string;
  proficiencyLevel: ProficiencyLevel | null;
}

export interface CandidateProject {
  id?: number;
  projectName: string;
  description: string | null;
  technologiesUsed: string | null;
  projectUrl: string | null;
  startDate: string | null;
  endDate: string | null;
}

export interface CandidateSkillEntry {
  skillId: number;
  skillName: string;
  proficiencyLevel: ProficiencyLevel | null;
  yearsOfExperience: number | null;
}

export interface CandidateProfile {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  countryId: number | null;
  countryName: string | null;
  nationalityCountryId: number | null;
  nationalityCountryName: string | null;
  phoneCountryCode: string | null;
  stateProvince: string | null;
  city: string | null;
  address: string | null;
  timeZoneId: number | null;
  timeZoneDisplayName: string | null;
  workAuthorizationStatus: WorkAuthorizationStatus | null;
  workAuthorizationDetails: string | null;
  currentJobTitle: string | null;
  currentCompany: string | null;
  yearsOfExperience: number | null;
  preferredLocation: string | null;
  employmentPreference: string | null;
  linkedInUrl: string | null;
  portfolioUrl: string | null;
  currentSalary: number | null;
  expectedSalary: number | null;
  salaryCurrency: string | null;
  noticePeriodDays: number | null;
  resumeFileName: string | null;
  resumeUploadedAt: string | null;
  resumeParseStatus: ResumeParseStatus;
  summary: string | null;
  standing: CandidateStanding;
  education: Education[];
  experience: Experience[];
  certifications: Certification[];
  languages: CandidateLanguage[];
  projects: CandidateProject[];
  skills: CandidateSkillEntry[];
}

export interface CandidateListItem {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  currentJobTitle: string | null;
  yearsOfExperience: number | null;
  countryName: string | null;
  standing: CandidateStanding;
}

export interface UpdateCandidateProfileRequest {
  countryId: number | null;
  nationalityCountryId: number | null;
  phoneCountryCode: string | null;
  stateProvince: string | null;
  city: string | null;
  address: string | null;
  timeZoneId: number | null;
  workAuthorizationStatus: WorkAuthorizationStatus | null;
  workAuthorizationDetails: string | null;
  currentJobTitle: string | null;
  currentCompany: string | null;
  yearsOfExperience: number | null;
  preferredLocation: string | null;
  employmentPreference: string | null;
  linkedInUrl: string | null;
  portfolioUrl: string | null;
  currentSalary: number | null;
  expectedSalary: number | null;
  salaryCurrency: string | null;
  noticePeriodDays: number | null;
  summary: string | null;
  education: Education[];
  experience: Experience[];
  certifications: Certification[];
  languages: CandidateLanguage[];
  projects: CandidateProject[];
  skills: { skillId: number; proficiencyLevel: ProficiencyLevel | null; yearsOfExperience: number | null }[];
}

export interface CandidateSearchFilter {
  countryId?: number;
  skillIds?: number[];
  minYearsExperience?: number;
  maxYearsExperience?: number;
  educationText?: string;
  maxNoticePeriodDays?: number;
  locationText?: string;
  search?: string;
}
