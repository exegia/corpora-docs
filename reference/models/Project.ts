/** A scholarly project; scriptural types require languages (FR-006), categorized types require a category (FR-007). */
export interface Project {
  /** Project identity. */
  id: string
  /** Project name. */
  name: string
  /** Project description. */
  description: string | null
  /** Workflow status. */
  status: ProjectStatus
  /** Document type that drives conversion. */
  type: DocumentType | null
  /** Source languages for scriptural types; empty when not applicable. */
  language: LanguageType[] | null
  /** Content category for categorized types. */
  category: CategoryType | null
  /** Creating user; never null (FR-015). */
  creatorId: string
  /** Owning organization. */
  organizationId: string | null
  /** Creation time. */
  createdAt: string
  /** Last update time. */
  updatedAt: string
}
