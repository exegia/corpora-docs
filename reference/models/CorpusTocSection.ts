/** One toc.yml section row (mirrors corpus-archive's CorpusSection). */
export interface CorpusTocSection {
  /** Section title. */
  title: string
  /** Node count. */
  nodes: number | null
  /** Word count. */
  words: number | null
}
