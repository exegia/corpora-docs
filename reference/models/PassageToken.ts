/** Token within a passage. */
export interface PassageToken {
  /** Token text. */
  text: string
  /** Following whitespace or punctuation. */
  after: string
  /** Node number. */
  node: number | null
}
