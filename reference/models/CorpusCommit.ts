/** One commit from the corpus' nested .git, newest first. */
export interface CorpusCommit {
  /** Commit record identity. */
  id: string
  /** Parent corpus document. */
  documentId: string
  /** Commit SHA. */
  sha: string
  /** Commit message. */
  message: string
  /** Author name. */
  authorName: string | null
  /** Author email. */
  authorEmail: string | null
  /** Branch name. */
  branch: string | null
  /** Commit timestamp. */
  committedAt: string | null
}
