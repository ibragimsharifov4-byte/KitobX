import test from 'node:test'
import assert from 'node:assert/strict'
import { isbn } from '../src/isbn.js'

test('ISBN-10 accepts X and separators',()=>assert.equal(isbn('0-8044-2957-X'),'080442957X'))
test('ISBN-13 removes spaces',()=>assert.equal(isbn('978 0 306 40615 7'),'9780306406157'))
test('Rejects incorrect checksums',()=>assert.equal(isbn('9780306406158'),''))
test('Rejects other EAN prefixes',()=>assert.equal(isbn('4006381333931'),''))
