export function isbn(value) {
  const code=value.toUpperCase().replace(/[\s-]/g,'')
  if (/^\d{9}[\dX]$/.test(code)) {
    return [...code].reduce((sum,c,i)=>sum+(10-i)*(c==='X'?10:Number(c)),0)%11===0 ? code : ''
  }
  if (!/^97[89]\d{10}$/.test(code)) return ''
  return [...code].reduce((sum,c,i)=>sum+Number(c)*(i%2?3:1),0)%10===0 ? code : ''
}
