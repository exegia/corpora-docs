/** Cross-reference to another corpus location. */
export interface Reference {
  /** Target corpus. */
  corpus: string
  /** Target document. */
  document: string
  /** Target node, or the whole document. */
  node: number | null
  /** Optional Unicode scalar range; requires a block node. */
  range: TextRange | null
}
