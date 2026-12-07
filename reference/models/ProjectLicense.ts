/** Licence attached to a project. agreed_at pairs with agreed_by_user_id under a check constraint; pending exactly when agreed_at is null. */
export interface ProjectLicense {
  /** Project. */
  projectId: string
  /** Licence. */
  licenceId: string
  /** Agreement timestamp; null while pending. */
  agreedAt: string | null
  /** Agreeing user; null together with agreed_at. */
  agreedByUserId: string | null
}
