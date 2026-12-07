/** Navigation section entry. */
export interface SectionEntry {
  /** Section title. */
  title: string
  /** Section reference. */
  ref: string
  /** Node type. */
  otype: string | null
  /** Number of children. */
  childCount: number | null
  /** Node count. */
  nodes: number | null
  /** Word count. */
  words: number | null
  /** Children truncated. */
  truncated: boolean | null
}
