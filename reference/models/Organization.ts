/** Organization or institution owning projects. */
export interface Organization {
  /** Organization identity. */
  id: string
  /** Organization name. */
  name: string
  /** Organization website. */
  website: string | null
  /** Creation time. */
  createdAt: string
}
