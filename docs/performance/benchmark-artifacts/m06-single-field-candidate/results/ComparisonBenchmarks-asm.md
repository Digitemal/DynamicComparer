## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.TypedComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rdi
       lea       rdx,[rbp-38]
       lea       rsi,[rbp-30]
       mov       rdi,rbx
       call      qword ptr [71F95C5C47B0]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rbx,[rbx+18]
       mov       r15,[rbp-30]
       mov       r14,[rbp-38]
       cmp       [rbx],bl
       cmp       r15,r14
       je        near ptr M00_L15
       test      r15,r15
       je        near ptr M00_L02
       test      r14,r14
       je        near ptr M00_L03
       mov       rax,[rbx+10]
       test      rax,rax
       je        near ptr M00_L12
       mov       rsi,offset Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass21_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       cmp       [rax+18],rsi
       jne       near ptr M00_L11
       mov       rbx,[rax+8]
       mov       r13,[rbx+8]
       mov       rax,[rbx+10]
       mov       rsi,offset ComparisonBenchmarks+<>c.<Setup>b__8_0(Item)
       cmp       [rax+18],rsi
       jne       short M00_L06
       mov       r12d,[r15+10]
       mov       edx,[r14+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r13],rsi
       jne       short M00_L07
       cmp       r12d,edx
       setg      r13b
       movzx     r13d,r13b
       mov       esi,0FFFFFFFF
       cmovl     r13d,esi
M00_L00:
       cmp       byte ptr [rbx+18],0
       jne       short M00_L08
       mov       eax,r13d
M00_L01:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L02:
       cmp       byte ptr [rbx+18],0
       jne       short M00_L04
       jmp       short M00_L05
M00_L03:
       cmp       byte ptr [rbx+18],0
       jne       short M00_L05
M00_L04:
       mov       eax,1
       jmp       short M00_L01
M00_L05:
       mov       eax,0FFFFFFFF
       jmp       short M00_L01
M00_L06:
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r12d,eax
       mov       rax,[rbx+10]
       mov       rsi,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M00_L07:
       mov       rdi,r13
       mov       esi,r12d
       mov       r11,71F95A670670
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L08:
       mov       rdi,[rbx]
       mov       rsi,[rdi+30]
       mov       rsi,[rsi]
       mov       rax,[rsi+18]
       test      rax,rax
       je        short M00_L09
       mov       rdi,rax
       jmp       short M00_L10
M00_L09:
       mov       rsi,71F95C51EFC0
       call      qword ptr [71F95B53F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdi,rax
M00_L10:
       mov       esi,r13d
       call      qword ptr [71F95C53C030]
       jmp       near ptr M00_L01
M00_L11:
       mov       rsi,r15
       mov       rdx,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L01
M00_L12:
       xor       r13d,r13d
       mov       rsi,[rbx+8]
       cmp       dword ptr [rsi+8],0
       jle       short M00_L15
M00_L13:
       mov       rsi,[rbx+8]
       cmp       r13d,[rsi+8]
       jae       short M00_L16
       mov       rax,[rsi+r13*8+10]
       mov       rsi,r15
       mov       rdx,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       short M00_L14
       inc       r13d
       mov       rax,[rbx+8]
       cmp       [rax+8],r13d
       jg        short M00_L13
       jmp       short M00_L15
M00_L14:
       jmp       near ptr M00_L01
M00_L15:
       xor       eax,eax
       jmp       near ptr M00_L01
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 453
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```
```assembly
; ComparisonBenchmarks+<>c.<Setup>b__8_0(Item)
       mov       eax,[rsi+10]
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       mov       rdx,rsi
       mov       [rbp-8C],rdx
       mov       rsi,rdi
       mov       [rbp-94],rsi
       xor       edi,edi
       mov       [rbp-9C],rdi
       mov       ecx,0FFFFFFFF
       mov       [rbp-84],ecx
       xor       r8d,r8d
       mov       [rbp-0A4],r8
       lea       rdi,[rbp-80]
       call      qword ptr [71F95B17D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rbp-8C]
       mov       rsi,[rbp-94]
       mov       rdi,[rbp-9C]
       mov       ecx,[rbp-84]
       mov       r8,[rbp-0A4]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rdi,[rbp-80]
       call      qword ptr [71F95B17D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       add       rsp,88
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 162
```
**No valid ILOffsetMap and HotColdInfo**
Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass21_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.LegacyArrayDispatch()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rdi
       lea       rdx,[rbp-38]
       lea       rsi,[rbp-30]
       mov       rdi,rbx
       call      qword ptr [79602B3A47B0]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rbx,[rbx+30]
       mov       r15,[rbp-30]
       mov       r14,[rbp-38]
       cmp       [rbx],bl
       cmp       r15,r14
       je        near ptr M00_L13
       test      r15,r15
       je        near ptr M00_L02
       test      r14,r14
       je        near ptr M00_L03
       mov       rsi,[rbx+8]
       cmp       dword ptr [rsi+8],1
       jne       near ptr M00_L09
       cmp       dword ptr [rsi+8],0
       jbe       near ptr M00_L14
       mov       rbx,[rsi+10]
       mov       rsi,offset ComparisonBenchmarks+<>c__DisplayClass8_0.<Setup>b__3(Item, Item)
       cmp       [rbx+18],rsi
       jne       near ptr M00_L08
       mov       rbx,[rbx+8]
       mov       r13,[rbx+8]
       mov       rax,[rbx+10]
       mov       rsi,offset ComparisonBenchmarks+<>c.<Setup>b__8_2(Item)
       cmp       [rax+18],rsi
       jne       short M00_L04
       mov       r12d,[r15+10]
       mov       edx,[r14+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r13],rsi
       jne       short M00_L05
       cmp       r12d,edx
       setg      al
       movzx     eax,al
       mov       esi,0FFFFFFFF
       cmovl     eax,esi
M00_L00:
       cmp       byte ptr [rbx+18],0
       jne       short M00_L06
M00_L01:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L02:
       mov       eax,0FFFFFFFF
       jmp       short M00_L01
M00_L03:
       mov       eax,1
       jmp       short M00_L01
M00_L04:
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r12d,eax
       mov       rax,[rbx+10]
       mov       rsi,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M00_L05:
       mov       rdi,r13
       mov       esi,r12d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M00_L00
M00_L06:
       cmp       eax,80000000
       je        short M00_L07
       mov       esi,80000000
       mov       edx,eax
       neg       edx
       cmp       eax,7FFFFFFF
       mov       eax,edx
       cmove     eax,esi
       jmp       short M00_L01
M00_L07:
       mov       eax,7FFFFFFF
       jmp       short M00_L01
M00_L08:
       mov       rsi,r15
       mov       rdx,r14
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       short M00_L01
M00_L09:
       xor       r13d,r13d
       jmp       short M00_L11
M00_L10:
       mov       rsi,[rbx+8]
       cmp       r13d,[rsi+8]
       jae       short M00_L14
       mov       rax,[rsi+r13*8+10]
       mov       rsi,r15
       mov       rdx,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       short M00_L12
       inc       r13d
M00_L11:
       mov       rsi,[rbx+8]
       cmp       [rsi+8],r13d
       jg        short M00_L10
       jmp       short M00_L13
M00_L12:
       jmp       near ptr M00_L01
M00_L13:
       xor       eax,eax
       jmp       near ptr M00_L01
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 410
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```
```assembly
; ComparisonBenchmarks+<>c__DisplayClass8_0.<Setup>b__3(Item, Item)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rdx
       mov       r14,[rbx+8]
       mov       rax,[rbx+10]
       mov       rdi,offset ComparisonBenchmarks+<>c.<Setup>b__8_2(Item)
       cmp       [rax+18],rdi
       jne       short M02_L01
       mov       r13d,[rsi+10]
       mov       edx,[r15+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r14],rsi
       jne       short M02_L02
       cmp       r13d,edx
       setg      al
       movzx     eax,al
       mov       esi,0FFFFFFFF
       cmovl     eax,esi
M02_L00:
       cmp       byte ptr [rbx+18],0
       jne       short M02_L03
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L01:
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r13d,eax
       mov       rax,[rbx+10]
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M02_L02:
       mov       rdi,r14
       mov       esi,r13d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M02_L00
M02_L03:
       mov       ecx,7FFFFFFF
       mov       edx,80000000
       mov       edi,eax
       neg       edi
       cmp       eax,7FFFFFFF
       cmovne    edx,edi
       cmp       eax,80000000
       mov       eax,edx
       cmove     eax,ecx
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 183
```
```assembly
; ComparisonBenchmarks+<>c.<Setup>b__8_2(Item)
       mov       eax,[rsi+10]
       ret
; Total bytes of code 4
```

