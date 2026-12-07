/** Library corpora loaded alongside a project's dataset. */
export interface ProjectCorpusLink {
  /** Project. */
  projectId: string
  /** Library corpus. */
  corpusId: string
  /** Link creation time. */
  linkedAt: string
}
