/** A single token with its exact trailing separator. */
export interface Token {
  /** Token text without normalization. */
  text: string
  /** Exact following whitespace or punctuation. */
  after: string
}
