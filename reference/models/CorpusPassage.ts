/** Text passage from a corpus. */
export interface CorpusPassage {
  /** Passage reference. */
  ref: string
  /** Plain text. */
  text: string
  /** Node number. */
  node: number | null
  /** Tokenized form. */
  tokens: PassageToken[] | null
}
