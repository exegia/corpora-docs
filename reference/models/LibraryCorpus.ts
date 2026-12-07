/** Published corpus in the library catalog. */
export interface LibraryCorpus {
  /** Unique corpus identifier. */
  uid: string
  /** Display name. */
  name: string
  /** Primary language. */
  language: string | null
  /** Corpus type. */
  type: string | null
  /** Content category. */
  category: string | null
  /** Corpus version. */
  version: string
  /** Availability flag. */
  available: boolean
}
